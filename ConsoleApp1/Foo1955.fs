namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1955 =
    | Foo of Foo1954
    | Bar

[<RequireQualifiedAccess>]
module Foo1955 =
    let foo: Foo1955 = Foo1955.Foo Foo1954.foo

    let tryGetFoo (foo: Foo1955) : Foo1954 option =
        match foo with
        | Foo1955.Foo foo -> Some foo
        | Foo1955.Bar -> None
