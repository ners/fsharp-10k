namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo996 = Foo of Foo995 | Bar

[<RequireQualifiedAccess>]
module Foo996 =
    let foo: Foo996 = Foo996.Foo Foo995.foo
