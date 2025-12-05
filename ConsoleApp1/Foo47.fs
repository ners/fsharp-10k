namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo47 =
    | Foo of Foo46
    | Bar

[<RequireQualifiedAccess>]
module Foo47 =
    let foo: Foo47 = Foo47.Foo Foo46.foo

    let tryGetFoo (foo: Foo47) : Foo46 option =
        match foo with
        | Foo47.Foo foo -> Some foo
        | Foo47.Bar -> None
