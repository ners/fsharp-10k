namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1977 =
    | Foo of Foo1976
    | Bar

[<RequireQualifiedAccess>]
module Foo1977 =
    let foo: Foo1977 = Foo1977.Foo Foo1976.foo

    let tryGetFoo (foo: Foo1977) : Foo1976 option =
        match foo with
        | Foo1977.Foo foo -> Some foo
        | Foo1977.Bar -> None
