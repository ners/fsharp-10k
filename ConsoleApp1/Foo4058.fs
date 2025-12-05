namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4058 =
    | Foo of Foo4057
    | Bar

[<RequireQualifiedAccess>]
module Foo4058 =
    let foo: Foo4058 = Foo4058.Foo Foo4057.foo

    let tryGetFoo (foo: Foo4058) : Foo4057 option =
        match foo with
        | Foo4058.Foo foo -> Some foo
        | Foo4058.Bar -> None
