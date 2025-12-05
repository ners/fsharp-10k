namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1939 =
    | Foo of Foo1938
    | Bar

[<RequireQualifiedAccess>]
module Foo1939 =
    let foo: Foo1939 = Foo1939.Foo Foo1938.foo

    let tryGetFoo (foo: Foo1939) : Foo1938 option =
        match foo with
        | Foo1939.Foo foo -> Some foo
        | Foo1939.Bar -> None
