namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2229 =
    | Foo of Foo2228
    | Bar

[<RequireQualifiedAccess>]
module Foo2229 =
    let foo: Foo2229 = Foo2229.Foo Foo2228.foo

    let tryGetFoo (foo: Foo2229) : Foo2228 option =
        match foo with
        | Foo2229.Foo foo -> Some foo
        | Foo2229.Bar -> None
