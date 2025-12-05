namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4993 =
    | Foo of Foo4992
    | Bar

[<RequireQualifiedAccess>]
module Foo4993 =
    let foo: Foo4993 = Foo4993.Foo Foo4992.foo

    let tryGetFoo (foo: Foo4993) : Foo4992 option =
        match foo with
        | Foo4993.Foo foo -> Some foo
        | Foo4993.Bar -> None
