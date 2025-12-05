namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8991 =
    | Foo of Foo8990
    | Bar

[<RequireQualifiedAccess>]
module Foo8991 =
    let foo: Foo8991 = Foo8991.Foo Foo8990.foo

    let tryGetFoo (foo: Foo8991) : Foo8990 option =
        match foo with
        | Foo8991.Foo foo -> Some foo
        | Foo8991.Bar -> None
