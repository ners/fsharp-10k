namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2174 =
    | Foo of Foo2173
    | Bar

[<RequireQualifiedAccess>]
module Foo2174 =
    let foo: Foo2174 = Foo2174.Foo Foo2173.foo

    let tryGetFoo (foo: Foo2174) : Foo2173 option =
        match foo with
        | Foo2174.Foo foo -> Some foo
        | Foo2174.Bar -> None
