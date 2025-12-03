namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8119 = Foo of Foo8118 | Bar

[<RequireQualifiedAccess>]
module Foo8119 =
    let foo: Foo8119 = Foo8119.Foo Foo8118.foo
