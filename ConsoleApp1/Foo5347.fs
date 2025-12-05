namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5347 =
    | Foo of Foo5346
    | Bar

[<RequireQualifiedAccess>]
module Foo5347 =
    let foo: Foo5347 = Foo5347.Foo Foo5346.foo

    let tryGetFoo (foo: Foo5347) : Foo5346 option =
        match foo with
        | Foo5347.Foo foo -> Some foo
        | Foo5347.Bar -> None
