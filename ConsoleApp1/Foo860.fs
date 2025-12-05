namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo860 =
    | Foo of Foo859
    | Bar

[<RequireQualifiedAccess>]
module Foo860 =
    let foo: Foo860 = Foo860.Foo Foo859.foo

    let tryGetFoo (foo: Foo860) : Foo859 option =
        match foo with
        | Foo860.Foo foo -> Some foo
        | Foo860.Bar -> None
