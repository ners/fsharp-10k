namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo190 =
    | Foo of Foo189
    | Bar

[<RequireQualifiedAccess>]
module Foo190 =
    let foo: Foo190 = Foo190.Foo Foo189.foo

    let tryGetFoo (foo: Foo190) : Foo189 option =
        match foo with
        | Foo190.Foo foo -> Some foo
        | Foo190.Bar -> None
