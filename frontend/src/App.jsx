import React, { useMemo, useState, useEffect } from "react";
import { Provider, defaultTheme, Content, View, Heading, Flex, TextField, Button, Item, ListView } from "@adobe/react-spectrum";
import { ApolloClient, InMemoryCache, ApolloProvider, split, HttpLink, ApolloLink, useQuery, useMutation, useSubscription } from "@apollo/client";
import { getMainDefinition } from "@apollo/client/utilities";
import { createClient } from "graphql-ws";
import { GraphQLWsLink } from "@apollo/client/link/subscriptions";
import { GET_ALL_TASKS, CREATE_TASK, UPDATE_TASK_STATUS, TASK_UPDATED } from "./graphql/operations";

const HTTP_URL = import.meta.env.VITE_API_HTTP ?? "http://localhost:5000/graphql";
const WS_URL = import.meta.env.VITE_API_WS ?? "ws://localhost:5000/graphql";

function createApollo() {
  const httpLink = new HttpLink({ uri: HTTP_URL });

  const wsLink = new GraphQLWsLink(createClient({
    url: WS_URL,
    webSocketImpl: WebSocket
  }));

  const splitLink = split(
    ({ query }) => {
      const def = getMainDefinition(query);
      return def.kind === "OperationDefinition" && def.operation === "subscription";
    },
    wsLink,
    httpLink
  );

  return new ApolloClient({
    link: splitLink,
    cache: new InMemoryCache()
  });
}

function TasksUI() {
  const client = useMemo(() => createApollo(), []);
  return (
    <ApolloProvider client={client}>
      <Tasks />
    </ApolloProvider>
  );
}

function Tasks() {
  const { data, loading, error, refetch } = useQuery(GET_ALL_TASKS);
  const [createTask] = useMutation(CREATE_TASK);
  const [updateTaskStatus] = useMutation(UPDATE_TASK_STATUS);
  useSubscription(TASK_UPDATED, {
    onSubscriptionData: ({ client: c, subscriptionData }) => {
      // refetch or update cache
      refetch();
    }
  });

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");

  const add = async () => {
    if (!title.trim()) return;
    await createTask({ variables: { input: { title, description } } });
    setTitle("");
    setDescription("");
    refetch();
  };

  const toggle = async (task) => {
    const newStatus = task.status === "Pending" ? "Completed" : "Pending";
    await updateTaskStatus({ variables: { input: { id: task.id, status: newStatus } } });
    refetch();
  };

  return (
    <View padding="size-200">
      <Heading level={2}>Realtime To-Do</Heading>
      <Flex gap="size-100" marginTop="size-200">
        <TextField label="Title" value={title} onChange={setTitle} width="size-3600" />
        <TextField label="Description" value={description} onChange={setDescription} width="size-4600" />
        <Button variant="cta" onPress={add}>Add</Button>
      </Flex>

      <Heading level={3} marginTop="size-200">Tasks</Heading>

      {loading && <div>Loading...</div>}
      {error && <div>Error: {error.message}</div>}

      <ListView items={data?.getAllTasks ?? []} aria-label="tasks-list">
        {(item) => (
          <Item key={item.id}>
            <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
              <div>
                <strong>{item.title}</strong> — <small>{item.description}</small>
                <div><em>{item.status}</em></div>
              </div>
              <div>
                <Button onPress={() => toggle(item)}>{item.status === "Pending" ? "Mark Completed" : "Mark Pending"}</Button>
              </div>
            </div>
          </Item>
        )}
      </ListView>
    </View>
  );
}

export default function App() {
  return (
    <Provider theme={defaultTheme}>
      <Content>
        <TasksUI />
      </Content>
    </Provider>
  );
}
