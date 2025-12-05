namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5354 =
    | Foo of Foo5353
    | Bar

[<RequireQualifiedAccess>]
module Foo5354 =
    let foo: Foo5354 = Foo5354.Foo Foo5353.foo

    let tryGetFoo (foo: Foo5354) : Foo5353 option =
        match foo with
        | Foo5354.Foo foo -> Some foo
        | Foo5354.Bar -> None
