namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5809 =
    | Foo of Foo5808
    | Bar

[<RequireQualifiedAccess>]
module Foo5809 =
    let foo: Foo5809 = Foo5809.Foo Foo5808.foo

    let tryGetFoo (foo: Foo5809) : Foo5808 option =
        match foo with
        | Foo5809.Foo foo -> Some foo
        | Foo5809.Bar -> None
