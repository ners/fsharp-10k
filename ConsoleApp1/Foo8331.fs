namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8331 =
    | Foo of Foo8330
    | Bar

[<RequireQualifiedAccess>]
module Foo8331 =
    let foo: Foo8331 = Foo8331.Foo Foo8330.foo

    let tryGetFoo (foo: Foo8331) : Foo8330 option =
        match foo with
        | Foo8331.Foo foo -> Some foo
        | Foo8331.Bar -> None
