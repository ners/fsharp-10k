namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8525 =
    | Foo of Foo8524
    | Bar

[<RequireQualifiedAccess>]
module Foo8525 =
    let foo: Foo8525 = Foo8525.Foo Foo8524.foo

    let tryGetFoo (foo: Foo8525) : Foo8524 option =
        match foo with
        | Foo8525.Foo foo -> Some foo
        | Foo8525.Bar -> None
