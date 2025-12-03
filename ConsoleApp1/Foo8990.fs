namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8990 = Foo of Foo8989 | Bar

[<RequireQualifiedAccess>]
module Foo8990 =
    let foo: Foo8990 = Foo8990.Foo Foo8989.foo
