namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5164 =
    | Foo of Foo5163
    | Bar

[<RequireQualifiedAccess>]
module Foo5164 =
    let foo: Foo5164 = Foo5164.Foo Foo5163.foo

    let tryGetFoo (foo: Foo5164) : Foo5163 option =
        match foo with
        | Foo5164.Foo foo -> Some foo
        | Foo5164.Bar -> None
