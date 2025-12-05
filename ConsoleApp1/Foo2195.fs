namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2195 =
    | Foo of Foo2194
    | Bar

[<RequireQualifiedAccess>]
module Foo2195 =
    let foo: Foo2195 = Foo2195.Foo Foo2194.foo

    let tryGetFoo (foo: Foo2195) : Foo2194 option =
        match foo with
        | Foo2195.Foo foo -> Some foo
        | Foo2195.Bar -> None
