namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1923 =
    | Foo of Foo1922
    | Bar

[<RequireQualifiedAccess>]
module Foo1923 =
    let foo: Foo1923 = Foo1923.Foo Foo1922.foo

    let tryGetFoo (foo: Foo1923) : Foo1922 option =
        match foo with
        | Foo1923.Foo foo -> Some foo
        | Foo1923.Bar -> None
