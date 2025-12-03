namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo978 = Foo of Foo977 | Bar

[<RequireQualifiedAccess>]
module Foo978 =
    let foo: Foo978 = Foo978.Foo Foo977.foo
