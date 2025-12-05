namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8612 =
    | Foo of Foo8611
    | Bar

[<RequireQualifiedAccess>]
module Foo8612 =
    let foo: Foo8612 = Foo8612.Foo Foo8611.foo

    let tryGetFoo (foo: Foo8612) : Foo8611 option =
        match foo with
        | Foo8612.Foo foo -> Some foo
        | Foo8612.Bar -> None
