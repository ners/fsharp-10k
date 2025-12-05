namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2158 =
    | Foo of Foo2157
    | Bar

[<RequireQualifiedAccess>]
module Foo2158 =
    let foo: Foo2158 = Foo2158.Foo Foo2157.foo

    let tryGetFoo (foo: Foo2158) : Foo2157 option =
        match foo with
        | Foo2158.Foo foo -> Some foo
        | Foo2158.Bar -> None
