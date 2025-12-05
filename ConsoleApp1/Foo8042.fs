namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8042 =
    | Foo of Foo8041
    | Bar

[<RequireQualifiedAccess>]
module Foo8042 =
    let foo: Foo8042 = Foo8042.Foo Foo8041.foo

    let tryGetFoo (foo: Foo8042) : Foo8041 option =
        match foo with
        | Foo8042.Foo foo -> Some foo
        | Foo8042.Bar -> None
