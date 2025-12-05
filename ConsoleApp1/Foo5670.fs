namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5670 =
    | Foo of Foo5669
    | Bar

[<RequireQualifiedAccess>]
module Foo5670 =
    let foo: Foo5670 = Foo5670.Foo Foo5669.foo

    let tryGetFoo (foo: Foo5670) : Foo5669 option =
        match foo with
        | Foo5670.Foo foo -> Some foo
        | Foo5670.Bar -> None
