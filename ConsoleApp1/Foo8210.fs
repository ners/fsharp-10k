namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8210 = Foo of Foo8209 | Bar

[<RequireQualifiedAccess>]
module Foo8210 =
    let foo: Foo8210 = Foo8210.Foo Foo8209.foo
