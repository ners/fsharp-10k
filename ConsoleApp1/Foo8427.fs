namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8427 =
    | Foo of Foo8426
    | Bar

[<RequireQualifiedAccess>]
module Foo8427 =
    let foo: Foo8427 = Foo8427.Foo Foo8426.foo

    let tryGetFoo (foo: Foo8427) : Foo8426 option =
        match foo with
        | Foo8427.Foo foo -> Some foo
        | Foo8427.Bar -> None
