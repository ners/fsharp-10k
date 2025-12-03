namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9014 = Foo of Foo9013 | Bar

[<RequireQualifiedAccess>]
module Foo9014 =
    let foo: Foo9014 = Foo9014.Foo Foo9013.foo
