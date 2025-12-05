namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8992 =
    | Foo of Foo8991
    | Bar

[<RequireQualifiedAccess>]
module Foo8992 =
    let foo: Foo8992 = Foo8992.Foo Foo8991.foo

    let tryGetFoo (foo: Foo8992) : Foo8991 option =
        match foo with
        | Foo8992.Foo foo -> Some foo
        | Foo8992.Bar -> None
