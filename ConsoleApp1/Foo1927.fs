namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1927 =
    | Foo of Foo1926
    | Bar

[<RequireQualifiedAccess>]
module Foo1927 =
    let foo: Foo1927 = Foo1927.Foo Foo1926.foo

    let tryGetFoo (foo: Foo1927) : Foo1926 option =
        match foo with
        | Foo1927.Foo foo -> Some foo
        | Foo1927.Bar -> None
