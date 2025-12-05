namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4057 =
    | Foo of Foo4056
    | Bar

[<RequireQualifiedAccess>]
module Foo4057 =
    let foo: Foo4057 = Foo4057.Foo Foo4056.foo

    let tryGetFoo (foo: Foo4057) : Foo4056 option =
        match foo with
        | Foo4057.Foo foo -> Some foo
        | Foo4057.Bar -> None
