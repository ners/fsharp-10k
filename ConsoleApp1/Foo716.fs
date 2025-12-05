namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo716 =
    | Foo of Foo715
    | Bar

[<RequireQualifiedAccess>]
module Foo716 =
    let foo: Foo716 = Foo716.Foo Foo715.foo

    let tryGetFoo (foo: Foo716) : Foo715 option =
        match foo with
        | Foo716.Foo foo -> Some foo
        | Foo716.Bar -> None
