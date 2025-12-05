namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo155 =
    | Foo of Foo154
    | Bar

[<RequireQualifiedAccess>]
module Foo155 =
    let foo: Foo155 = Foo155.Foo Foo154.foo

    let tryGetFoo (foo: Foo155) : Foo154 option =
        match foo with
        | Foo155.Foo foo -> Some foo
        | Foo155.Bar -> None
