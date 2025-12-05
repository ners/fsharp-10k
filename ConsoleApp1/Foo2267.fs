namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2267 =
    | Foo of Foo2266
    | Bar

[<RequireQualifiedAccess>]
module Foo2267 =
    let foo: Foo2267 = Foo2267.Foo Foo2266.foo

    let tryGetFoo (foo: Foo2267) : Foo2266 option =
        match foo with
        | Foo2267.Foo foo -> Some foo
        | Foo2267.Bar -> None
