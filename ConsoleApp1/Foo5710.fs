namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5710 =
    | Foo of Foo5709
    | Bar

[<RequireQualifiedAccess>]
module Foo5710 =
    let foo: Foo5710 = Foo5710.Foo Foo5709.foo

    let tryGetFoo (foo: Foo5710) : Foo5709 option =
        match foo with
        | Foo5710.Foo foo -> Some foo
        | Foo5710.Bar -> None
