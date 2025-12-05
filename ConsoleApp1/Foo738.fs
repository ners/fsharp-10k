namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo738 =
    | Foo of Foo737
    | Bar

[<RequireQualifiedAccess>]
module Foo738 =
    let foo: Foo738 = Foo738.Foo Foo737.foo

    let tryGetFoo (foo: Foo738) : Foo737 option =
        match foo with
        | Foo738.Foo foo -> Some foo
        | Foo738.Bar -> None
