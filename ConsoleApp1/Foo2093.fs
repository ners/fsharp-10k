namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2093 =
    | Foo of Foo2092
    | Bar

[<RequireQualifiedAccess>]
module Foo2093 =
    let foo: Foo2093 = Foo2093.Foo Foo2092.foo

    let tryGetFoo (foo: Foo2093) : Foo2092 option =
        match foo with
        | Foo2093.Foo foo -> Some foo
        | Foo2093.Bar -> None
