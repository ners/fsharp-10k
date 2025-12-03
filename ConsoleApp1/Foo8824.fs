namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8824 = Foo of Foo8823 | Bar

[<RequireQualifiedAccess>]
module Foo8824 =
    let foo: Foo8824 = Foo8824.Foo Foo8823.foo
