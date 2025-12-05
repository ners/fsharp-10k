namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8810 =
    | Foo of Foo8809
    | Bar

[<RequireQualifiedAccess>]
module Foo8810 =
    let foo: Foo8810 = Foo8810.Foo Foo8809.foo

    let tryGetFoo (foo: Foo8810) : Foo8809 option =
        match foo with
        | Foo8810.Foo foo -> Some foo
        | Foo8810.Bar -> None
