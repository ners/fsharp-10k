namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo607 =
    | Foo of Foo606
    | Bar

[<RequireQualifiedAccess>]
module Foo607 =
    let foo: Foo607 = Foo607.Foo Foo606.foo

    let tryGetFoo (foo: Foo607) : Foo606 option =
        match foo with
        | Foo607.Foo foo -> Some foo
        | Foo607.Bar -> None
