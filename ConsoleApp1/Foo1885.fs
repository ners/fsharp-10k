namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1885 =
    | Foo of Foo1884
    | Bar

[<RequireQualifiedAccess>]
module Foo1885 =
    let foo: Foo1885 = Foo1885.Foo Foo1884.foo

    let tryGetFoo (foo: Foo1885) : Foo1884 option =
        match foo with
        | Foo1885.Foo foo -> Some foo
        | Foo1885.Bar -> None
