namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5865 =
    | Foo of Foo5864
    | Bar

[<RequireQualifiedAccess>]
module Foo5865 =
    let foo: Foo5865 = Foo5865.Foo Foo5864.foo

    let tryGetFoo (foo: Foo5865) : Foo5864 option =
        match foo with
        | Foo5865.Foo foo -> Some foo
        | Foo5865.Bar -> None
