namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8757 =
    | Foo of Foo8756
    | Bar

[<RequireQualifiedAccess>]
module Foo8757 =
    let foo: Foo8757 = Foo8757.Foo Foo8756.foo

    let tryGetFoo (foo: Foo8757) : Foo8756 option =
        match foo with
        | Foo8757.Foo foo -> Some foo
        | Foo8757.Bar -> None
