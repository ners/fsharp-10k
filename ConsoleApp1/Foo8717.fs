namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8717 =
    | Foo of Foo8716
    | Bar

[<RequireQualifiedAccess>]
module Foo8717 =
    let foo: Foo8717 = Foo8717.Foo Foo8716.foo

    let tryGetFoo (foo: Foo8717) : Foo8716 option =
        match foo with
        | Foo8717.Foo foo -> Some foo
        | Foo8717.Bar -> None
