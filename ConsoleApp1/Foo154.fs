namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo154 =
    | Foo of Foo153
    | Bar

[<RequireQualifiedAccess>]
module Foo154 =
    let foo: Foo154 = Foo154.Foo Foo153.foo

    let tryGetFoo (foo: Foo154) : Foo153 option =
        match foo with
        | Foo154.Foo foo -> Some foo
        | Foo154.Bar -> None
