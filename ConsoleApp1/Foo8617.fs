namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8617 =
    | Foo of Foo8616
    | Bar

[<RequireQualifiedAccess>]
module Foo8617 =
    let foo: Foo8617 = Foo8617.Foo Foo8616.foo

    let tryGetFoo (foo: Foo8617) : Foo8616 option =
        match foo with
        | Foo8617.Foo foo -> Some foo
        | Foo8617.Bar -> None
