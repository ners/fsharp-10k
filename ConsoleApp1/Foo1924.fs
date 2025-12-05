namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1924 =
    | Foo of Foo1923
    | Bar

[<RequireQualifiedAccess>]
module Foo1924 =
    let foo: Foo1924 = Foo1924.Foo Foo1923.foo

    let tryGetFoo (foo: Foo1924) : Foo1923 option =
        match foo with
        | Foo1924.Foo foo -> Some foo
        | Foo1924.Bar -> None
