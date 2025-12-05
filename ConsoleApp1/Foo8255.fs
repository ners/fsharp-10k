namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8255 =
    | Foo of Foo8254
    | Bar

[<RequireQualifiedAccess>]
module Foo8255 =
    let foo: Foo8255 = Foo8255.Foo Foo8254.foo

    let tryGetFoo (foo: Foo8255) : Foo8254 option =
        match foo with
        | Foo8255.Foo foo -> Some foo
        | Foo8255.Bar -> None
