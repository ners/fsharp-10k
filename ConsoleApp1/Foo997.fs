namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo997 = Foo of Foo996 | Bar

[<RequireQualifiedAccess>]
module Foo997 =
    let foo: Foo997 = Foo997.Foo Foo996.foo
