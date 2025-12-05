namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5852 =
    | Foo of Foo5851
    | Bar

[<RequireQualifiedAccess>]
module Foo5852 =
    let foo: Foo5852 = Foo5852.Foo Foo5851.foo

    let tryGetFoo (foo: Foo5852) : Foo5851 option =
        match foo with
        | Foo5852.Foo foo -> Some foo
        | Foo5852.Bar -> None
