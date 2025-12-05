namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3314 =
    | Foo of Foo3313
    | Bar

[<RequireQualifiedAccess>]
module Foo3314 =
    let foo: Foo3314 = Foo3314.Foo Foo3313.foo

    let tryGetFoo (foo: Foo3314) : Foo3313 option =
        match foo with
        | Foo3314.Foo foo -> Some foo
        | Foo3314.Bar -> None
