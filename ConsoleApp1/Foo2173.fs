namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2173 =
    | Foo of Foo2172
    | Bar

[<RequireQualifiedAccess>]
module Foo2173 =
    let foo: Foo2173 = Foo2173.Foo Foo2172.foo

    let tryGetFoo (foo: Foo2173) : Foo2172 option =
        match foo with
        | Foo2173.Foo foo -> Some foo
        | Foo2173.Bar -> None
