namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5332 =
    | Foo of Foo5331
    | Bar

[<RequireQualifiedAccess>]
module Foo5332 =
    let foo: Foo5332 = Foo5332.Foo Foo5331.foo

    let tryGetFoo (foo: Foo5332) : Foo5331 option =
        match foo with
        | Foo5332.Foo foo -> Some foo
        | Foo5332.Bar -> None
