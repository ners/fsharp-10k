namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8993 =
    | Foo of Foo8992
    | Bar

[<RequireQualifiedAccess>]
module Foo8993 =
    let foo: Foo8993 = Foo8993.Foo Foo8992.foo

    let tryGetFoo (foo: Foo8993) : Foo8992 option =
        match foo with
        | Foo8993.Foo foo -> Some foo
        | Foo8993.Bar -> None
