namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo875 = Foo of Foo874 | Bar

[<RequireQualifiedAccess>]
module Foo875 =
    let foo: Foo875 = Foo875.Foo Foo874.foo
