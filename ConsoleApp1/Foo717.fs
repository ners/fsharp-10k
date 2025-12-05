namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo717 =
    | Foo of Foo716
    | Bar

[<RequireQualifiedAccess>]
module Foo717 =
    let foo: Foo717 = Foo717.Foo Foo716.foo

    let tryGetFoo (foo: Foo717) : Foo716 option =
        match foo with
        | Foo717.Foo foo -> Some foo
        | Foo717.Bar -> None
