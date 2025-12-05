namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5163 =
    | Foo of Foo5162
    | Bar

[<RequireQualifiedAccess>]
module Foo5163 =
    let foo: Foo5163 = Foo5163.Foo Foo5162.foo

    let tryGetFoo (foo: Foo5163) : Foo5162 option =
        match foo with
        | Foo5163.Foo foo -> Some foo
        | Foo5163.Bar -> None
