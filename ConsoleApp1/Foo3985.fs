namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3985 =
    | Foo of Foo3984
    | Bar

[<RequireQualifiedAccess>]
module Foo3985 =
    let foo: Foo3985 = Foo3985.Foo Foo3984.foo

    let tryGetFoo (foo: Foo3985) : Foo3984 option =
        match foo with
        | Foo3985.Foo foo -> Some foo
        | Foo3985.Bar -> None
