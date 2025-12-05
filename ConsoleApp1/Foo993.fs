namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo993 =
    | Foo of Foo992
    | Bar

[<RequireQualifiedAccess>]
module Foo993 =
    let foo: Foo993 = Foo993.Foo Foo992.foo

    let tryGetFoo (foo: Foo993) : Foo992 option =
        match foo with
        | Foo993.Foo foo -> Some foo
        | Foo993.Bar -> None
